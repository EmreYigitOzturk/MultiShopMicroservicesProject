using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Discount.Dtos;
using MultiShop.Discount.Services;

namespace MultiShop.Discount.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        public DiscountsController(IDiscountService discountService)
        {
            _discountService = discountService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var coupons = await _discountService.GetAllAsync();
            return Ok(coupons);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var coupon = await _discountService.GetByIdAsync(id);
            if (coupon == null)
                return NotFound();
            return Ok(coupon);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCouponDto createCouponDto)
        {
            await _discountService.CreateAsync(createCouponDto);
            return CreatedAtAction(nameof(GetById), new { id = createCouponDto.Code }, createCouponDto);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCouponDto updateCouponDto)
        {
            await _discountService.UpdateAsync(updateCouponDto);
            return NoContent();
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _discountService.DeleteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

    }
}
