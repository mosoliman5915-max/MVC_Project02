using AutoMapper;
using MVC_Project02.ViewModel.Members;
using MVC_Project02.Entities;
using MVC_Project02.ViewModel.Members;
using MVC_Project02.ViewModels.Members;

namespace MVC_Project02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
        // from member to member view model
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            // from member to member details view

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(s => $" {s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(s => s.MemberSubscription.Select(mp => mp.Plan.Name).FirstOrDefault()))
                 .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(s => s.MemberSubscription.Any()
                 ? s.MemberSubscription.First().StartDate.ToShortDateString() : null))
                 .ForMember(d => d.MemberShipEndDate, o => o.MapFrom(s => s.MemberSubscription.Any()
                 ? s.MemberSubscription.First().EndDate.ToShortDateString() : null))
                 .ForMember(d => d.MembershipStatus, o => o.Ignore());



            // from create member view model to member

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            // from update member view model to member

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D=>D.Name, o=>o.Ignore())
                .AfterMap((src, dest) => 
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt= DateTime.UtcNow;
                });
           


        }
    }
}
