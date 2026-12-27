#include "terra/terra_types.h"
#include <stdlib.h>

const char* terra_result_string(terra_result_t res) {
    switch (res) {
        case TERRA_OK:                   return "TERRA_OK";
        case TERRA_ERR_GENERIC:          return "TERRA_ERR_GENERIC";
        case TERRA_ERR_INVALID_ARGUMENT: return "TERRA_ERR_INVALID_ARGUMENT";
        case TERRA_ERR_OUT_OF_MEMORY:    return "TERRA_ERR_OUT_OF_MEMORY";
        case TERRA_ERR_OUT_OF_BOUNDS:    return "TERRA_ERR_OUT_OF_BOUNDS";
        case TERRA_ERR_IO:               return "TERRA_ERR_IO";
        case TERRA_ERR_NOT_FOUND:        return "TERRA_ERR_NOT_FOUND";
        case TERRA_ERR_CACHE_MISS:       return "TERRA_ERR_CACHE_MISS";
        case TERRA_ERR_UNSUPPORTED:      return "TERRA_ERR_UNSUPPORTED";
        case TERRA_ERR_CORRUPTED:        return "TERRA_ERR_CORRUPTED";
        case TERRA_ERR_BUSY:             return "TERRA_ERR_BUSY";
        case TERRA_ERR_QUEUE_FULL:       return "TERRA_ERR_QUEUE_FULL";
        default:                         return "TERRA_ERR_UNKNOWN";
    }
}

static void* default_alloc(void* user_data, size_t size) {
    (void)user_data;
    return malloc(size);
}

static void* default_realloc(void* user_data, void* ptr, size_t new_size) {
    (void)user_data;
    return realloc(ptr, new_size);
}

static void default_free(void* user_data, void* ptr) {
    (void)user_data;
    free(ptr);
}

terra_allocator_t terra_get_default_allocator(void) {
    terra_allocator_t alloc;
    alloc.alloc = default_alloc;
    alloc.realloc = default_realloc;
    alloc.free = default_free;
    alloc.user_data = NULL;
    return alloc;
}
