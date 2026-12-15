using AutoMapper;
using Contracts.Dtos.Payment;
using Mvc.ViewModels;

namespace Mvc.Profiles;

public class PaymentProfile : Profile
{
	public PaymentProfile()
	{
		#region Creación
		CreateMap<PaymentViewModel, PaymentCreateDto>().ReverseMap();
		#endregion

		#region Lectura
		CreateMap<PaymentReadDto, PaymentViewModel>().ReverseMap();
		#endregion

		#region Actualización
		CreateMap<PaymentViewModel, PaymentUpdateDto>().ReverseMap();
		#endregion
	}
}
