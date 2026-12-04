using Application.DTOs.SessaoLeitura;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping;

public class SessaoLeituraProfile : Profile
{
    public SessaoLeituraProfile()
    {
        CreateMap<SessaoLeitura, SessaoLeituraDto>();
        CreateMap<CreateSessaoLeituraDto, SessaoLeitura>();
    }
}
