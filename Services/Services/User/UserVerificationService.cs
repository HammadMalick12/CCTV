using AutoMapper;
using Common.Email;
using DAO;
using DTO.DTOs.User;
using Entities.User;
using Logging;
using Microsoft.Extensions.Configuration;
using Services.IServices.Email;
using Services.IServices.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Services.User
{
    public class UserVerificationService : IUserVerificationService
    {
        private readonly IRepository<Cs_user_email_verification> _UserEmailVerificationRepository;
        private readonly IEmailService _emailService;
        private readonly ILogging _logging;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public UserVerificationService(
            IRepository<Cs_user_email_verification> userEmailVerificationRepository,
            IEmailService emailService,
            ILogging logging,
            IConfiguration configuration,
            IMapper mapper)
        {
            _UserEmailVerificationRepository = userEmailVerificationRepository;
            _emailService = emailService;
            _logging = logging;
            _configuration = configuration;
            _mapper = mapper;
        }

        public void SendUserEmailVerificationEmail(UserEmailVerificationDTO userEmailVerificationDTO)
        {
        }
    }

}
