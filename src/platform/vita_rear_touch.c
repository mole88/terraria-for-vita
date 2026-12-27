#include "terra/vita_rear_touch.h"
#include <ctype.h>

uint32_t vita_rear_zone(const vita_rear_panel_t* panel, int32_t x, int32_t y) {
    if (!panel) return 0;

    int64_t w = (int64_t)panel->max_x - panel->min_x;
    int64_t h = (int64_t)panel->max_y - panel->min_y;
    if (w <= 0 || h <= 0) return 0;

    if (x < panel->min_x || x > panel->max_x || y < panel->min_y || y > panel->max_y) {
        return 0;
    }

    int64_t fx = ((int64_t)x - panel->min_x) * 1000 / w;
    int64_t fy = ((int64_t)y - panel->min_y) * 1000 / h;

    if (fy < VITA_REAR_UPPER_END) {
        if (fx < VITA_REAR_LEFT_END) {
            return VITA_REAR_UPPER_LEFT;
        } else if (fx > VITA_REAR_RIGHT_START) {
            return VITA_REAR_UPPER_RIGHT;
        }
    } else if (fy > VITA_REAR_LOWER_START) {
        if (fx < VITA_REAR_LEFT_END) {
            return VITA_REAR_LOWER_LEFT;
        } else if (fx > VITA_REAR_RIGHT_START) {
            return VITA_REAR_LOWER_RIGHT;
        }
    }

    return 0; /* In middle deadband */
}

uint32_t vita_rear_debounce_update(vita_rear_debounce_t* state, uint32_t raw_mask, uint64_t now_us, uint64_t hold_us) {
    if (!state) return 0;

    uint32_t active = 0;
    for (int i = 0; i < VITA_REAR_ZONES; i++) {
        uint32_t bit = (1u << i);
        if (!(raw_mask & bit)) {
            /* Finger released, reset timer immediately */
            state->since_us[i] = 0;
            continue;
        }

        /* The previous contact bit marks a new press; timestamp zero is valid. */
        if (!(state->raw_mask & bit)) {
            state->since_us[i] = now_us;
        }

        /* If held for at least hold_us, report as active */
        if (now_us >= state->since_us[i] && (now_us - state->since_us[i]) >= hold_us) {
            active |= bit;
        }
    }

    state->raw_mask = raw_mask & ((1u << VITA_REAR_ZONES) - 1u);
    return active;
}

bool vita_rear_opt_out(const char* text, size_t length) {
    if (!text || length == 0) return false;

    size_t start = 0;
    size_t end = length;

    while (start < end && isspace((unsigned char)text[start])) {
        start++;
    }
    while (end > start && isspace((unsigned char)text[end - 1])) {
        end--;
    }

    if (end - start != 3) {
        return false;
    }

    return (tolower((unsigned char)text[start]) == 'o' &&
            tolower((unsigned char)text[start + 1]) == 'f' &&
            tolower((unsigned char)text[start + 2]) == 'f');
}
