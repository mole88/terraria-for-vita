cmake_minimum_required(VERSION 3.20)
project(TerrariaVitaSupport LANGUAGES C)

add_library(terra_support STATIC
    src/core/terra_types.c
    src/platform/terra_front_touch.c
    src/platform/vita_rear_touch.c
)
target_include_directories(terra_support PUBLIC "${CMAKE_CURRENT_SOURCE_DIR}/include")
set_target_properties(terra_support PROPERTIES
    C_STANDARD 17
    C_STANDARD_REQUIRED ON
    C_EXTENSIONS OFF
)

include(CTest)
if(BUILD_TESTING)
    add_executable(terra_support_tests tests/test_support.c)
    target_link_libraries(terra_support_tests PRIVATE terra_support)
    set_target_properties(terra_support_tests PROPERTIES
        C_STANDARD 17
        C_STANDARD_REQUIRED ON
        C_EXTENSIONS OFF
    )

    foreach(case_name IN ITEMS
        core.result_codes core.allocator
        front.press_tap front.reorder_suppress front.hold_drag
        front.input_bounds front.time_and_buffer
        rear.zones rear.debounce rear.opt_out
    )
        add_test(NAME "${case_name}" COMMAND terra_support_tests "${case_name}")
    endforeach()
endif()
