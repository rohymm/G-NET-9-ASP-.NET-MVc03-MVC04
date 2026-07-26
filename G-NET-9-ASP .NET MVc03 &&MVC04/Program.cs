using AutoMapper;
using GymManagementSystem.Models; // Make sure this matches your actual Entities namespace
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

// ==========================================
// 1. HealthRecordViewModel
// ==========================================
namespace GymManagementSystem.ViewModels
{
    public class HealthRecordViewModel
    {
        [Required(ErrorMessage = "Height is required.")]
        [Range(50, 300, ErrorMessage = "Please enter a valid height in cm.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(20, 300, ErrorMessage = "Please enter a valid weight in kg.")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Blood type is required.")]
        [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid blood type format (e.g., A+, O-).")]
        public string BloodType { get; set; }

        public string Note { get; set; }
    }
}

// ==========================================
// 2. CreateMemberViewModel
// ==========================================
namespace GymManagementSystem.ViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(11, ErrorMessage = "Phone cannot exceed 11 characters.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Egyptian phone number. Must start with 010, 011, 012, or 015.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        public string BuildingNo { get; set; }

        [MaxLength(30, ErrorMessage = "Street cannot exceed 30 characters.")]
        public string Street { get; set; }

        [MaxLength(30, ErrorMessage = "City cannot exceed 30 characters.")]
        public string City { get; set; }

        // Handles the uploaded profile picture from the client
        public IFormFile Photo { get; set; }

        [Required(ErrorMessage = "Health records are required during registration.")]
        public HealthRecordViewModel HealthRecord { get; set; }
    }
}

// ==========================================
// 3. MemberToUpdateViewModel
// ==========================================
namespace GymManagementSystem.ViewModels
{
    public class MemberToUpdateViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(11, ErrorMessage = "Phone cannot exceed 11 characters.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Egyptian phone number. Must start with 010, 011, 012, or 015.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        public string BuildingNo { get; set; }

        [MaxLength(30, ErrorMessage = "Street cannot exceed 30 characters.")]
        public string Street { get; set; }

        [MaxLength(30, ErrorMessage = "City cannot exceed 30 characters.")]
        public string City { get; set; }

        public IFormFile Photo { get; set; }

        public string ExistingPhotoPath { get; set; }
    }
}

// ==========================================
// 4. MemberProfile (AutoMapper Configuration)
// ==========================================
namespace GymManagementSystem.Profiles
{
    public class MemberProfile : Profile
    {
        public MemberProfile()
        {
            // Map HealthRecordViewModel <-> HealthRecord Entity
            CreateMap<HealthRecordViewModel, HealthRecord>().ReverseMap();

            // Map CreateMemberViewModel -> Member Entity
            CreateMap<CreateMemberViewModel, Member>()
                // Map the flattened address properties to the Address owned type/complex type
                .ForPath(dest => dest.Address.BuildingNo, opt => opt.MapFrom(src => src.BuildingNo))
                .ForPath(dest => dest.Address.Street, opt => opt.MapFrom(src => src.Street))
                .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City))
                // Ignore Photo mapping here since IFormFile needs to be processed into a string path in the Controller
                .ForMember(dest => dest.Photo, opt => opt.Ignore());

            // Map MemberToUpdateViewModel <-> Member Entity
            CreateMap<MemberToUpdateViewModel, Member>()
                .ForPath(dest => dest.Address.BuildingNo, opt => opt.MapFrom(src => src.BuildingNo))
                .ForPath(dest => dest.Address.Street, opt => opt.MapFrom(src => src.Street))
                .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ReverseMap()
                // Map back from Entity to ViewModel for the Edit GET action
                .ForMember(dest => dest.BuildingNo, opt => opt.MapFrom(src => src.Address != null ? src.Address.BuildingNo : null))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address != null ? src.Address.Street : null))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address != null ? src.Address.City : null))
                .ForMember(dest => dest.ExistingPhotoPath, opt => opt.MapFrom(src => src.Photo))
                .ForMember(dest => dest.Photo, opt => opt.Ignore());
        }
    }
}