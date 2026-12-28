#define PEANUT_GB_IS_LITTLE_ENDIAN 1
#define PEANUT_GB_12_COLOUR 0

#define WALNUT_GB_IS_LITTLE_ENDIAN 1
#define WALNUT_GB_12_COLOUR 0
#define WALNUT_FULL_GBC_SUPPORT 0

#define MINIGB_APU_AUDIO_FORMAT_S16SYS 1
#define ENABLE_SOUND 0

#if ENABLE_SOUND
#include "minigb_apu.h"
uint8_t audio_read(uint16_t addr);
void audio_write(uint16_t addr, uint8_t val);

#include "peanut_gb.h"

static struct minigb_apu_ctx apu;

uint8_t audio_read(uint16_t addr)
{
    return minigb_apu_audio_read(&apu, addr);
}

void audio_write(uint16_t addr, uint8_t val)
{
    minigb_apu_audio_write(&apu, addr, val);
}

struct minigb_apu_ctx *audio_ctx()
{
    return &apu;
}
#else
#include "peanut_gb.h"
#endif /* ENABLE_SOUND */
