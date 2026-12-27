#ifndef TERRA_TYPES_H
#define TERRA_TYPES_H

#include <stdint.h>
#include <stddef.h>
#include <stdbool.h>

#ifdef __cplusplus
extern "C" {
#endif

/* Standard error/status codes across all subsystems */
typedef enum terra_result {
    TERRA_OK                    =  0,
    TERRA_ERR_GENERIC           = -1,
    TERRA_ERR_INVALID_ARGUMENT  = -2,
    TERRA_ERR_OUT_OF_MEMORY     = -3,
    TERRA_ERR_OUT_OF_BOUNDS     = -4,
    TERRA_ERR_IO                = -5,
    TERRA_ERR_NOT_FOUND         = -6,
    TERRA_ERR_CACHE_MISS        = -7, /* Cache miss is strictly distinct from air/empty! */
    TERRA_ERR_UNSUPPORTED       = -8,
    TERRA_ERR_CORRUPTED         = -9,
    TERRA_ERR_BUSY              = -10,
    TERRA_ERR_QUEUE_FULL        = -11
} terra_result_t;

/* Stringify error code for logging and assertions */
const char* terra_result_string(terra_result_t res);

/* Standard 2D coordinate primitives */
typedef struct terra_vec2 {
    float x;
    float y;
} terra_vec2_t;

typedef struct terra_vec2i {
    int32_t x;
    int32_t y;
} terra_vec2i_t;

typedef struct terra_rect {
    float x;
    float y;
    float w;
    float h;
} terra_rect_t;

typedef struct terra_recti {
    int32_t x;
    int32_t y;
    int32_t w;
    int32_t h;
} terra_recti_t;

typedef struct terra_color {
    uint8_t r;
    uint8_t g;
    uint8_t b;
    uint8_t a;
} terra_color_t;

/* Memory Allocator Interface and Accounting */
typedef void* (*terra_alloc_fn)(void* user_data, size_t size);
typedef void* (*terra_realloc_fn)(void* user_data, void* ptr, size_t new_size);
typedef void  (*terra_free_fn)(void* user_data, void* ptr);

typedef struct terra_allocator {
    terra_alloc_fn   alloc;
    terra_realloc_fn realloc;
    terra_free_fn    free;
    void*            user_data;
} terra_allocator_t;

typedef struct terra_memory_stats {
    size_t live_bytes;
    size_t peak_bytes;
    size_t allocation_count;
    size_t budget_bytes;
} terra_memory_stats_t;

/* Default system heap allocator wrapper */
terra_allocator_t terra_get_default_allocator(void);

#ifdef __cplusplus
}
#endif

#endif /* TERRA_TYPES_H */
