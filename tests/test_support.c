#include "terra/terra_front_touch.h"
#include "terra/terra_types.h"
#include "terra/vita_rear_touch.h"

#include <limits.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define CHECK(expr) do { \
    if (!(expr)) { \
        fprintf(stderr, "%s:%d: %s\n", __FILE__, __LINE__, #expr); \
        return EXIT_FAILURE; \
    } \
} while (0)

static int result_codes(void)
{
    static const struct { terra_result_t code; const char *name; } cases[] = {
        {TERRA_OK, "TERRA_OK"}, {TERRA_ERR_GENERIC, "TERRA_ERR_GENERIC"},
        {TERRA_ERR_INVALID_ARGUMENT, "TERRA_ERR_INVALID_ARGUMENT"},
        {TERRA_ERR_OUT_OF_MEMORY, "TERRA_ERR_OUT_OF_MEMORY"},
        {TERRA_ERR_OUT_OF_BOUNDS, "TERRA_ERR_OUT_OF_BOUNDS"},
        {TERRA_ERR_IO, "TERRA_ERR_IO"}, {TERRA_ERR_NOT_FOUND, "TERRA_ERR_NOT_FOUND"},
        {TERRA_ERR_CACHE_MISS, "TERRA_ERR_CACHE_MISS"},
        {TERRA_ERR_UNSUPPORTED, "TERRA_ERR_UNSUPPORTED"},
        {TERRA_ERR_CORRUPTED, "TERRA_ERR_CORRUPTED"}, {TERRA_ERR_BUSY, "TERRA_ERR_BUSY"},
        {TERRA_ERR_QUEUE_FULL, "TERRA_ERR_QUEUE_FULL"}
    };
    for (size_t i = 0; i < sizeof(cases) / sizeof(cases[0]); ++i) {
        CHECK(strcmp(terra_result_string(cases[i].code), cases[i].name) == 0);
    }
    CHECK(strcmp(terra_result_string((terra_result_t)42), "TERRA_ERR_UNKNOWN") == 0);
    return EXIT_SUCCESS;
}

static int allocator(void)
{
    static const unsigned char expected[] = {7, 42, 0, 255};
    terra_allocator_t a = terra_get_default_allocator();
    CHECK(a.alloc && a.realloc && a.free);
    CHECK(a.user_data == NULL);

    unsigned char *p = a.alloc(a.user_data, sizeof(expected));
    CHECK(p != NULL);
    memcpy(p, expected, sizeof(expected));

    unsigned char *q = a.realloc(a.user_data, p, 2 * sizeof(expected));
    if (q == NULL) {
        a.free(a.user_data, p);
        CHECK(q != NULL);
    }
    int equal = memcmp(q, expected, sizeof(expected)) == 0;
    a.free(a.user_data, q);
    CHECK(equal);
    return EXIT_SUCCESS;
}

static terra_input_frame_t front_contact(int32_t id, float x, float y)
{
    terra_input_frame_t frame = {0};
    frame.touch_count = 1;
    frame.touches[0] = (terra_touch_t){id, x, y};
    return frame;
}

static int front_press_tap(void)
{
    terra_front_touch_t state;
    terra_touch_gesture_t out[2] = {0};
    terra_front_touch_init(&state);
    CHECK(!state.down && !state.cursor_visible);
    CHECK(state.cursor_x == 480.0f && state.cursor_y == 272.0f);

    terra_input_frame_t frame = front_contact(3, 25.0f, 60.0f);
    CHECK(terra_front_touch_update(&state, &frame, 100, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_PRESS && out[0].id == 3);
    CHECK(out[0].duration_us == 0 && out[0].x == 25.0f && out[0].start_y == 60.0f);
    CHECK(state.cursor_visible);

    frame.touch_count = 0;
    CHECK(terra_front_touch_update(&state, &frame, 200, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_TAP && out[0].id == 3);
    CHECK(out[0].duration_us == 100 && out[0].flags == 0);
    CHECK(!state.down && state.presses == 1 && state.taps == 1);
    return EXIT_SUCCESS;
}

static int front_reorder_suppress(void)
{
    terra_front_touch_t state;
    terra_touch_gesture_t out[2] = {0};
    terra_front_touch_init(&state);

    terra_input_frame_t frame = front_contact(17, 100.0f, 200.0f);
    CHECK(terra_front_touch_update(&state, &frame, 10, out, 2) == 1);
    terra_touch_t primary = frame.touches[0];
    terra_touch_t secondary = {29, 300.0f, 400.0f};
    frame.touch_count = 2;
    frame.touches[0] = secondary;
    frame.touches[1] = primary;
    CHECK(terra_front_touch_update(&state, &frame, 20, out, 2) == 0);
    CHECK(frame.touches[0].id == 17 && frame.touches[1].id == 29);
    CHECK(state.reorders == 1 && state.presses == 1);

    frame.touch_count = 1;
    frame.touches[0] = secondary;
    CHECK(terra_front_touch_update(&state, &frame, 30, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_TAP && out[0].id == 17);
    CHECK(state.blocked && frame.touch_count == 0);

    frame.touch_count = 1;
    CHECK(terra_front_touch_update(&state, &frame, 40, out, 2) == 0);
    CHECK(frame.touch_count == 0 && state.suppressed_frames == 2);
    CHECK(terra_front_touch_update(&state, &frame, 50, out, 2) == 0);
    CHECK(!state.blocked);
    frame.touch_count = 1;
    CHECK(terra_front_touch_update(&state, &frame, 60, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_PRESS && out[0].id == 29);
    return EXIT_SUCCESS;
}

static int front_hold_drag(void)
{
    terra_front_touch_t state;
    terra_touch_gesture_t out[2] = {0};
    terra_front_touch_init(&state);

    uint64_t start = 25;
    terra_input_frame_t frame = front_contact(4, 100.0f, 200.0f);
    CHECK(terra_front_touch_update(&state, &frame, start, out, 2) == 1);
    frame.touches[0].x += TERRA_FRONT_TOUCH_SLOP_PX;
    CHECK(terra_front_touch_update(&state, &frame, start + TERRA_FRONT_TOUCH_HOLD_US - 1, out, 2) == 0);
    CHECK(terra_front_touch_update(&state, &frame, start + TERRA_FRONT_TOUCH_HOLD_US, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_HOLD_BEGIN && out[0].flags == TERRA_TOUCH_FLAG_HELD);
    CHECK(out[0].duration_us == TERRA_FRONT_TOUCH_HOLD_US);

    frame.touches[0].x += 1.0f;
    CHECK(terra_front_touch_update(&state, &frame, start + TERRA_FRONT_TOUCH_HOLD_US + 1, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_DRAG_BEGIN);
    CHECK(out[0].flags == (TERRA_TOUCH_FLAG_HELD | TERRA_TOUCH_FLAG_DRAGGED));
    CHECK(out[0].start_x == 100.0f && out[0].x == 111.0f);
    CHECK(terra_front_touch_update(&state, &frame, start + TERRA_FRONT_TOUCH_HOLD_US + 2, out, 2) == 0);
    frame.touch_count = 0;
    CHECK(terra_front_touch_update(&state, &frame, start + TERRA_FRONT_TOUCH_HOLD_US + 3, out, 2) == 1);
    CHECK(out[0].kind == TERRA_TOUCH_GESTURE_RELEASE && state.taps == 0 && state.releases == 1);
    return EXIT_SUCCESS;
}

static int front_input_bounds(void)
{
    terra_front_touch_t state;
    terra_touch_gesture_t out[2] = {0};
    terra_front_touch_init(&state);

    terra_input_frame_t frame = front_contact(5, NAN, 2000.0f);
    frame.touch_count = UINT8_MAX;
    frame.touches[1] = (terra_touch_t){6, -12.0f, 18.0f};
    frame.touches[2] = (terra_touch_t){7, 1700.0f, -20.0f};
    frame.touches[3] = (terra_touch_t){8, 24.0f, 0.0f};
    CHECK(terra_front_touch_update(&state, &frame, 100, out, 2) == 1);
    CHECK(frame.touch_count == TERRA_MAX_TOUCHES);
    CHECK(out[0].x == 0.0f && out[0].y == TERRA_FRONT_TOUCH_SCREEN_H - 1.0f);
    CHECK(frame.touches[1].x == 0.0f && frame.touches[1].y == 18.0f);
    CHECK(frame.touches[2].x == TERRA_FRONT_TOUCH_SCREEN_W - 1.0f && frame.touches[2].y == 0.0f);
    return EXIT_SUCCESS;
}

static int front_time_and_buffer(void)
{
    terra_front_touch_init(NULL);
    terra_front_touch_t state;
    terra_touch_gesture_t out = {.id = -30};
    terra_front_touch_init(&state);
    terra_input_frame_t frame = front_contact(8, 10.0f, 10.0f);
    CHECK(terra_front_touch_update(NULL, &frame, 100, &out, 1) == 0);
    CHECK(terra_front_touch_update(&state, NULL, 100, &out, 1) == 0);
    CHECK(terra_front_touch_update(&state, &frame, 100, &out, 0) == 0);
    CHECK(state.presses == 1 && out.id == -30);
    CHECK(terra_front_touch_update(&state, &frame, 99, NULL, 1) == 0);
    CHECK(!state.holding);
    frame.touch_count = 0;
    CHECK(terra_front_touch_update(&state, &frame, 98, &out, 1) == 1);
    CHECK(out.kind == TERRA_TOUCH_GESTURE_TAP && out.duration_us == 0);
    return EXIT_SUCCESS;
}

static int rear_zones(void)
{
    const vita_rear_panel_t panel = {100, 200, 1100, 1200};
    const vita_rear_panel_t degenerate = {1, 0, 1, 100};
    const vita_rear_panel_t wide = {INT32_MIN, INT32_MIN, INT32_MAX, INT32_MAX};
    CHECK(vita_rear_zone(&panel, 100, 200) == VITA_REAR_UPPER_LEFT);
    CHECK(vita_rear_zone(&panel, 1100, 200) == VITA_REAR_UPPER_RIGHT);
    CHECK(vita_rear_zone(&panel, 100, 1200) == VITA_REAR_LOWER_LEFT);
    CHECK(vita_rear_zone(&panel, 1100, 1200) == VITA_REAR_LOWER_RIGHT);
    CHECK(vita_rear_zone(&panel, 500, 300) == 0);
    CHECK(vita_rear_zone(&panel, 700, 300) == 0);
    CHECK(vita_rear_zone(&panel, 180, 650) == 0);
    CHECK(vita_rear_zone(&panel, 960, 750) == 0);
    CHECK(vita_rear_zone(&panel, 0, 0) == 0);
    CHECK(vita_rear_zone(&degenerate, 1, 10) == 0);
    CHECK(vita_rear_zone(NULL, 0, 0) == 0);
    CHECK(vita_rear_zone(&wide, INT32_MAX, INT32_MAX) == VITA_REAR_LOWER_RIGHT);
    return EXIT_SUCCESS;
}

static int rear_debounce(void)
{
    vita_rear_debounce_t state = {0};
    const uint32_t first = VITA_REAR_UPPER_LEFT;
    const uint32_t second = VITA_REAR_LOWER_RIGHT;
    const uint32_t bogus = UINT32_C(1) << 20;
    const uint64_t hold = VITA_REAR_HOLD_US;
    CHECK(vita_rear_debounce_update(NULL, first, 0, hold) == 0);
    CHECK(vita_rear_debounce_update(&state, first | bogus, 0, hold) == 0);
    CHECK(state.raw_mask == first);
    CHECK(vita_rear_debounce_update(&state, first | second, hold - 1, hold) == 0);
    CHECK(vita_rear_debounce_update(&state, first | second, hold, hold) == first);
    CHECK(vita_rear_debounce_update(&state, first | second, 2 * hold - 1, hold) == (first | second));
    CHECK(vita_rear_debounce_update(&state, second, 2 * hold, hold) == second);
    CHECK(state.since_us[0] == 0);
    CHECK(vita_rear_debounce_update(&state, first, 2 * hold + 1, hold) == 0);
    CHECK(vita_rear_debounce_update(&state, 0, 2 * hold + 2, hold) == 0);
    CHECK(state.raw_mask == 0);
    return EXIT_SUCCESS;
}

static int rear_opt_out(void)
{
    const char casefolded[] = "  \tOfF\r\n";
    const char interior_nul[] = {'o', 'f', '\0', 'f'};
    CHECK(vita_rear_opt_out("off", 3));
    CHECK(vita_rear_opt_out(casefolded, sizeof(casefolded) - 1));
    CHECK(!vita_rear_opt_out("on", 2));
    CHECK(!vita_rear_opt_out("off now", 7));
    CHECK(!vita_rear_opt_out("of", 2));
    CHECK(!vita_rear_opt_out(" ", 1));
    CHECK(!vita_rear_opt_out(interior_nul, sizeof(interior_nul)));
    CHECK(!vita_rear_opt_out(NULL, 1));
    CHECK(!vita_rear_opt_out("off", 0));
    return EXIT_SUCCESS;
}

int main(int argc, char **argv)
{
    static const struct { const char *name; int (*run)(void); } tests[] = {
        {"core.result_codes", result_codes},
        {"core.allocator", allocator},
        {"front.press_tap", front_press_tap},
        {"front.reorder_suppress", front_reorder_suppress},
        {"front.hold_drag", front_hold_drag},
        {"front.input_bounds", front_input_bounds},
        {"front.time_and_buffer", front_time_and_buffer},
        {"rear.zones", rear_zones},
        {"rear.debounce", rear_debounce},
        {"rear.opt_out", rear_opt_out}
    };
    if (argc != 2) {
        fprintf(stderr, "Pass exactly one test name.\n");
        return EXIT_FAILURE;
    }
    for (size_t i = 0; i < sizeof(tests) / sizeof(tests[0]); ++i) {
        if (strcmp(argv[1], tests[i].name) == 0) {
            return tests[i].run();
        }
    }
    fprintf(stderr, "Unknown test case: %s\n", argv[1]);
    return EXIT_FAILURE;
}
