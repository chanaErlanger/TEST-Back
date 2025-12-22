using System;
using AutoMapper;
using Back.models.DBModels;
using Back.models.studentDTO;

namespace Back
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity -> DTO (מה שהשרת מחזיר לקליינט)
            CreateMap<Student, StudentDTO>();
                

            // DTO -> Entity (בדרך כלל לעדכון)
            // אם את רוצה לאפשר Map של DTO חזרה לישות (למשל Update),
            // מומלץ להתעלם מהשדות שהשרת שולט עליהם.
            CreateMap<StudentDTO, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        }
    }
}
