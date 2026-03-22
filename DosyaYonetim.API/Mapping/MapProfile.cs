using AutoMapper;
using DosyaYonetim.API.DTOs;
using DosyaYonetim.API.Models;

namespace DosyaYonetim.API.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // ReverseMap sayesinde dönüştürme işlemi iki yönlü de çalışır
            CreateMap<Folder, FolderDto>().ReverseMap();
            CreateMap<Document, DocumentDto>().ReverseMap();
            CreateMap<AppUser, RegisterDto>().ReverseMap();
            CreateMap<AppUser, LoginDto>().ReverseMap();
        }
    }
}