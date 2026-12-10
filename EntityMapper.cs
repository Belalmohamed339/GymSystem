

using AutoMapper;
using GymSystem.Models.Entities;
using GymSystem.Models.ViewModels.SessionViewModel;
using GymSystem.Models.ViewModels.TrainerViewModel;

namespace GymSystem
{
    public class EntityMapper : Profile
    {

        public EntityMapper()
        {
            TrainerMapping();
            SessionMapping();

        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerIndexViewModel>().ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.address.ToString()));
            CreateMap<Trainer, TrainerDetailsViewModel>().ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.address.ToString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("dd MMM yyyy")));


            CreateMap<Trainer, TrainerEditViewModel>()
    .ForMember(dest => dest.BuildingNo, opt => opt.MapFrom(src => src.address.BuildingNo))
    .ForMember(dest => dest.street, opt => opt.MapFrom(src => src.address.Street))
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.address.City))
    .ReverseMap()
    .ForPath(dest => dest.address.BuildingNo, opt => opt.MapFrom(src => src.BuildingNo))
    .ForPath(dest => dest.address.Street, opt => opt.MapFrom(src => src.street))
    .ForPath(dest => dest.address.City, opt => opt.MapFrom(src => src.City));


            CreateMap<TrainerCreateViewModel, Trainer>()
     .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DateOfBirth))
     .ForMember(dest => dest.address, opt => opt.MapFrom(src => new Address
     {
         City = src.City,
         Street = src.street,
         BuildingNo = src.BuildingNo
     }));

            CreateMap<Trainer, TrainerDeleteViewModel>();
        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionIndexViewModel>();
            CreateMap<Session, SessionDetailsViewModel>();
                
        }
    }
}
