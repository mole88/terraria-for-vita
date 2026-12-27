#ifndef TERRA_INPUT_TYPES_H
#define TERRA_INPUT_TYPES_H

#include <stdint.h>

#define TERRA_MAX_TOUCHES 4

typedef struct terra_touch {
    int32_t id;
    float   x; /* Normalized to 960x544 framebuffer */
    float   y;
} terra_touch_t;

/* Single step input state */
typedef struct terra_input_frame {
    uint32_t      held_buttons;     /* Buttons held down */
    uint32_t      pressed_buttons;  /* Transitioned released -> pressed this step. Consumed ONCE. */
    uint32_t      released_buttons; /* Transitioned pressed -> released this step. */
    float         stick_lx;         /* Left stick [-1.0 .. 1.0], deadzone already applied by backend */
    float         stick_ly;
    float         stick_rx;         /* Right stick [-1.0 .. 1.0], deadzone already applied by backend */
    float         stick_ry;
    uint8_t       touch_count;
    terra_touch_t touches[TERRA_MAX_TOUCHES];
    uint8_t       rear_touch_count;
    terra_touch_t rear_touches[TERRA_MAX_TOUCHES];
} terra_input_frame_t;

#endif /* TERRA_INPUT_TYPES_H */
