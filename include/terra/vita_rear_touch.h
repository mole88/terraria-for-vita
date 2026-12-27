#ifndef VITA_REAR_TOUCH_H
#define VITA_REAR_TOUCH_H

#include <stddef.h>
#include <stdint.h>
#include <stdbool.h>

#ifdef __cplusplus
extern "C" {
#endif

/*
 * PS Vita Rear Touch Panel Mapper
 *
 * Maps rear touchpad corners to virtual shoulder/stick buttons:
 * - Upper-Left:  L2 (Virtual Left Trigger)
 * - Upper-Right: R2 (Virtual Right Trigger)
 * - Lower-Left:  L3 (Virtual Left Stick Click)
 * - Lower-Right: R3 (Virtual Right Stick Click)
 *
 * Implements:
 * 1. Geometric zone classification with center deadband (40-60% X, 45-55% Y)
 * 2. Temporal debounce requiring 30ms continuous contact before activation
 * 3. Immediate release on finger lift
 * 4. Opt-out file parser ("off")
 */

#define VITA_REAR_UPPER_LEFT  (1u << 0)
#define VITA_REAR_UPPER_RIGHT (1u << 1)
#define VITA_REAR_LOWER_LEFT  (1u << 2)
#define VITA_REAR_LOWER_RIGHT (1u << 3)
#define VITA_REAR_ZONES       4

#define VITA_REAR_HOLD_US     30000ULL /* 30ms continuous hold */
#define VITA_REAR_SAMPLE_US   2000ULL  /* 2ms sample reuse */

/* Thresholds in 1/1000 of the active area */
#define VITA_REAR_LEFT_END    400
#define VITA_REAR_RIGHT_START 600
#define VITA_REAR_UPPER_END   450
#define VITA_REAR_LOWER_START 550

typedef struct vita_rear_panel {
    int32_t min_x;
    int32_t min_y;
    int32_t max_x;
    int32_t max_y;
} vita_rear_panel_t;

typedef struct vita_rear_debounce {
    uint32_t raw_mask;
    uint64_t since_us[VITA_REAR_ZONES];
} vita_rear_debounce_t;

/* Classifies a single coordinate into a zone bitmask (0 if in deadband or outside) */
uint32_t vita_rear_zone(const vita_rear_panel_t* panel, int32_t x, int32_t y);

/* Updates debounce state and returns active debounced zone bitmask */
uint32_t vita_rear_debounce_update(vita_rear_debounce_t* state, uint32_t raw_mask, uint64_t now_us, uint64_t hold_us);

/* Parses text content of opt-out file. Returns true if file content is "off" */
bool vita_rear_opt_out(const char* text, size_t length);

#ifdef __cplusplus
}
#endif

#endif /* VITA_REAR_TOUCH_H */
