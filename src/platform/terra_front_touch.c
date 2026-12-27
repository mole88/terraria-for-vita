#include "terra/terra_front_touch.h"

#include <string.h>

void terra_front_touch_init(terra_front_touch_t* t)
{
    if (t == NULL) {
        return;
    }
    memset(t, 0, sizeof(*t));
    t->id = -1;
    t->cursor_x = TERRA_FRONT_TOUCH_SCREEN_W * 0.5f;
    t->cursor_y = TERRA_FRONT_TOUCH_SCREEN_H * 0.5f;
}

static float clampf(float v, float lo, float hi)
{
    if (!(v >= lo)) { /* also maps NaN to lo */
        return lo;
    }
    return v > hi ? hi : v;
}

static void emit(const terra_front_touch_t* t, uint8_t kind, uint64_t now_us, terra_touch_gesture_t* out,
                 uint32_t max_out, uint32_t* n)
{
    if (out == NULL || *n >= max_out) {
        return;
    }
    terra_touch_gesture_t* g = &out[(*n)++];
    memset(g, 0, sizeof(*g));
    g->kind = kind;
    g->flags = (uint8_t)((t->dragging ? TERRA_TOUCH_FLAG_DRAGGED : 0u) | (t->holding ? TERRA_TOUCH_FLAG_HELD : 0u));
    g->id = t->id;
    g->x = t->x;
    g->y = t->y;
    g->start_x = t->start_x;
    g->start_y = t->start_y;
    g->duration_us = now_us >= t->down_us ? now_us - t->down_us : 0u;
}

uint32_t terra_front_touch_update(terra_front_touch_t* t, terra_input_frame_t* frame, uint64_t now_us,
                                  terra_touch_gesture_t* out, uint32_t max_out)
{
    uint32_t n = 0;
    if (t == NULL || frame == NULL) {
        return 0;
    }
    uint32_t count = frame->touch_count > TERRA_MAX_TOUCHES ? (uint32_t)TERRA_MAX_TOUCHES : frame->touch_count;
    frame->touch_count = (uint8_t)count;
    for (uint32_t i = 0; i < count; ++i) {
        frame->touches[i].x = clampf(frame->touches[i].x, 0.0f, TERRA_FRONT_TOUCH_SCREEN_W - 1.0f);
        frame->touches[i].y = clampf(frame->touches[i].y, 0.0f, TERRA_FRONT_TOUCH_SCREEN_H - 1.0f);
    }

    if (t->blocked) {
        if (count == 0) {
            t->blocked = false;
        } else {
            frame->touch_count = 0;
            t->suppressed_frames++;
            return 0;
        }
    }

    if (t->down) {
        uint32_t k = count;
        for (uint32_t i = 0; i < count; ++i) {
            if (frame->touches[i].id == t->id) {
                k = i;
                break;
            }
        }
        if (k == count) { /* primary finger lifted */
            if (t->dragging || t->holding) {
                t->releases++;
                emit(t, (uint8_t)TERRA_TOUCH_GESTURE_RELEASE, now_us, out, max_out, &n);
            } else {
                t->taps++;
                emit(t, (uint8_t)TERRA_TOUCH_GESTURE_TAP, now_us, out, max_out, &n);
            }
            t->down = false;
            t->dragging = false;
            t->holding = false;
            t->id = -1;
            if (count > 0) {
                t->blocked = true;
                frame->touch_count = 0;
                t->suppressed_frames++;
            }
            return n;
        }
        if (k != 0) { /* controller reordered its reports: primary back to slot 0 */
            terra_touch_t p = frame->touches[k];
            memmove(&frame->touches[1], &frame->touches[0], (size_t)k * sizeof(terra_touch_t));
            frame->touches[0] = p;
            t->reorders++;
        }
        t->x = frame->touches[0].x;
        t->y = frame->touches[0].y;
        t->cursor_x = t->x;
        t->cursor_y = t->y;
        float dx = t->x - t->start_x;
        float dy = t->y - t->start_y;
        if (!t->dragging && dx * dx + dy * dy > TERRA_FRONT_TOUCH_SLOP_PX * TERRA_FRONT_TOUCH_SLOP_PX) {
            t->dragging = true;
            t->drags++;
            emit(t, (uint8_t)TERRA_TOUCH_GESTURE_DRAG_BEGIN, now_us, out, max_out, &n);
        } else if (!t->dragging && !t->holding && now_us >= t->down_us &&
                   now_us - t->down_us >= TERRA_FRONT_TOUCH_HOLD_US) {
            t->holding = true;
            t->holds++;
            emit(t, (uint8_t)TERRA_TOUCH_GESTURE_HOLD_BEGIN, now_us, out, max_out, &n);
        }
        return n;
    }

    if (count > 0) {
        t->down = true;
        t->dragging = false;
        t->holding = false;
        t->id = frame->touches[0].id;
        t->start_x = t->x = frame->touches[0].x;
        t->start_y = t->y = frame->touches[0].y;
        t->down_us = now_us;
        t->cursor_visible = true;
        t->cursor_x = t->x;
        t->cursor_y = t->y;
        t->presses++;
        emit(t, (uint8_t)TERRA_TOUCH_GESTURE_PRESS, now_us, out, max_out, &n);
    }
    return n;
}
