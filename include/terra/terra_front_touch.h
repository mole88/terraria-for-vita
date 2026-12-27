#ifndef TERRA_FRONT_TOUCH_H
#define TERRA_FRONT_TOUCH_H

/*
 * Tracks the primary touch in 960x544 input coordinates. Coordinates are
 * clamped to that space. The primary finger stays in slot zero when the
 * reports are reordered; after it lifts, resting fingers are ignored until
 * all fingers have lifted. The caller owns the state and supplies timestamps.
 * Uses only synthetic-compatible input data: no allocation or on-device API.
 */

#include <stdbool.h>
#include <stdint.h>

#include "terra/terra_input_types.h"

#ifdef __cplusplus
extern "C" {
#endif

#define TERRA_FRONT_TOUCH_SCREEN_W     960.0f
#define TERRA_FRONT_TOUCH_SCREEN_H     544.0f
#define TERRA_FRONT_TOUCH_SLOP_PX      10.0f     /* movement that turns a press into a drag */
#define TERRA_FRONT_TOUCH_HOLD_US      250000ull /* stationary press that becomes a hold */
#define TERRA_FRONT_TOUCH_MAX_GESTURES 2u        /* upper bound per update call */

typedef enum terra_touch_gesture_kind {
    TERRA_TOUCH_GESTURE_NONE = 0,
    TERRA_TOUCH_GESTURE_PRESS = 1,      /* primary finger down */
    TERRA_TOUCH_GESTURE_TAP = 2,        /* released without drag or hold */
    TERRA_TOUCH_GESTURE_HOLD_BEGIN = 3, /* stationary for TERRA_FRONT_TOUCH_HOLD_US */
    TERRA_TOUCH_GESTURE_DRAG_BEGIN = 4, /* moved more than TERRA_FRONT_TOUCH_SLOP_PX */
    TERRA_TOUCH_GESTURE_RELEASE = 5     /* released after a drag or hold */
} terra_touch_gesture_kind_t;

#define TERRA_TOUCH_FLAG_DRAGGED 0x01u
#define TERRA_TOUCH_FLAG_HELD    0x02u

typedef struct terra_touch_gesture {
    uint8_t  kind;  /* terra_touch_gesture_kind_t */
    uint8_t  flags; /* TERRA_TOUCH_FLAG_* */
    uint16_t reserved;
    int32_t  id;    /* touch report id of the primary finger */
    float    x, y;  /* current position; TAP / RELEASE: last known position */
    float    start_x, start_y;
    uint64_t duration_us;
} terra_touch_gesture_t;

typedef struct terra_front_touch {
    bool     down;
    bool     dragging;
    bool     holding;
    bool     blocked; /* primary lifted, other fingers still down */
    int32_t  id;
    float    start_x, start_y;
    float    x, y;
    uint64_t down_us;
    bool     cursor_visible;
    float    cursor_x, cursor_y;
    uint32_t presses, taps, holds, drags, releases, reorders, suppressed_frames;
} terra_front_touch_t;

void terra_front_touch_init(terra_front_touch_t* t);

/* Stabilises frame->touches in place and writes up to max_out gestures to out
 * (out may be NULL). Returns the number of gestures written. */
uint32_t terra_front_touch_update(terra_front_touch_t* t, terra_input_frame_t* frame, uint64_t now_us,
                                  terra_touch_gesture_t* out, uint32_t max_out);

#ifdef __cplusplus
}
#endif

#endif /* TERRA_FRONT_TOUCH_H */
