using AutoMapper;
using ECommerce.Core.Entities;
using ECommerce.MVC.ViewModels;

namespace ECommerce.MVC.Mapping
{
    public class CategoryProflie : Profile
    {
        public CategoryProflie()
        {
            CreateMap< CategoryVM, Category>().ForMember(x=>x.Id,opt=>opt.Ignore());
            CreateMap<Category, CategoryVM>();

            CreateMap<Product, ProductVM>()
           .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
           .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.Images.Select(i => i.ImageURL).ToList()));

            CreateMap<Product, ProductVM>()
           .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
           .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.Images.Select(i => i.ImageURL).ToList()))
           .ForMember(dest => dest.AverageRating, opt => opt.Ignore()) // I will Set manually in controller
           .ForMember(dest => dest.ReviewCount, opt => opt.Ignore()); //  I will Set manually in controller
        

        CreateMap<CreateProductVM, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.CartItems, opt => opt.Ignore());

            CreateMap<UpdateProductVM, Product>()
                .ForMember(dest => dest.Images, opt => opt.Ignore()) 
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.CartItems, opt => opt.Ignore());

            // ProductImages mapping
            CreateMap<ProductImages, ProductImageVM>().ReverseMap();

            CreateMap<Product, UpdateProductVM>()
            .ForMember(dest => dest.ExistingImages, opt => opt.Ignore());


			CreateMap<Cart, CartVM>();

			CreateMap<CartItem, CartItemVM>()
				.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
				.ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
					src.Product.Images.FirstOrDefault() != null
						? src.Product.Images.FirstOrDefault().ImageURL
						: "/images/no-image.png"))
				.ForMember(dest => dest.StockAvailable, opt => opt.MapFrom(src => src.Product.StockQuantity));


            CreateMap<Wishlist, WishlistVM>();
            CreateMap<WishlistItem, WishlistItemVM>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
                    src.Product.Images.FirstOrDefault() != null
                        ? src.Product.Images.FirstOrDefault().ImageURL
                        : "/images/no-image.png"))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Product.Discount))
                .ForMember(dest => dest.StockQuantity, opt => opt.MapFrom(src => src.Product.StockQuantity))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Product.Category.Name));

            // Review mappings
            CreateMap<Review, ReviewVM>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName ?? src.User.UserName));

            CreateMap<CreateReviewVM, Review>();
            // Order mappings
            CreateMap<Order, OrderVM>()
                .ForMember(dest => dest.DiscountAmount, opt => opt.MapFrom(src => src.DiscountAmount));

            CreateMap<OrderItem, OrderItemVM>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
                    src.Product.Images.FirstOrDefault() != null
                        ? src.Product.Images.FirstOrDefault().ImageURL
                        : "/images/no-image.png"));

            CreateMap<Coupon, CouponVM>();
        }
    }
}
