using MultiShop.Discount.Dtos;

namespace MultiShop.Discount.Services
{
    public interface IDiscountService
    {
        Task<List<ResultCouponDto>> GetAllAsync();
        Task<GetByIdCouponDto> GetByIdAsync(int couponId);
        Task CreateAsync(CreateCouponDto createCouponDto);
        Task UpdateAsync(UpdateCouponDto updateCouponDto);
        Task<bool> DeleteAsync(int couponId);
    }
}
