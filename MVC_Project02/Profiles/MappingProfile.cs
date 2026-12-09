using AutoMapper;
using MVC_Project02.Entities;
using MVC_Project02.ViewModel.Members;
using MVC_Project02.ViewModel.Membership;

namespace MVC_Project02.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(s => s.Address != null
                    ? $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"
                    : string.Empty))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(s => s.MemberSubscription != null
                    ? s.MemberSubscription.Where(mp => mp.Plan != null).Select(mp => mp.Plan.Name).FirstOrDefault()
                    : null))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(s =>
                    s.MemberSubscription != null && s.MemberSubscription.Any()
                        ? s.MemberSubscription.First().StartDate.ToShortDateString()
                        : null))
                .ForMember(d => d.MemberShipEndDate, o => o.MapFrom(s =>
                    s.MemberSubscription != null && s.MemberSubscription.Any()
                        ? s.MemberSubscription.First().EndDate.ToShortDateString()
                        : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address != null ? s.Address.BuildingNumber : 0))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address != null ? s.Address.Street : string.Empty))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address != null ? s.Address.City : string.Empty));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Address, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address ??= new Address();
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.UtcNow;
                });
        }

        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member != null ? src.Member.Name : string.Empty))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan != null ? src.Plan.Name : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                    src.StartDate <= DateTime.Now && src.EndDate >= DateTime.Now ? "Active" :
                    src.StartDate > DateTime.Now ? "Upcoming" : "Expired"));
        }
    }
}