using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Application.Common
{
    public record Error(string code , string Description, ErrorType Type =ErrorType.Failure)
    {
        public static Error Failure(string Code = "General.Failure" , string Description = "General Failure Description")
            => new Error(Code, Description , ErrorType.Failure  );
        public static Error Validation(string Code = "General.Validation", string Description = "General Validation Description")
            => new Error(Code, Description, ErrorType.Validation);
        public static Error NotFound(string Code = "General.NotFound", string Description = "General NotFound Description")
            => new Error(Code, Description, ErrorType.NotFound);
        public static Error Conflict(string Code = "General.Conflict", string Description = "General Conflict Description")
            => new Error(Code, Description, ErrorType.Conflict);
        public static Error Unauthorized(string Code = "General.Unauthorized", string Description = "General Unauthorized Description")
            => new Error(Code, Description, ErrorType.Unauthorized);
        public static Error Forbidden(string Code = "General.Forbidden", string Description = "General Forbidden Description")
            => new Error(Code, Description, ErrorType.Forbidden);
        public static Error InvalidCredential(string Code = "General.InvalidCredential", string Description = "General InvalidCredential Description")
            => new Error(Code, Description, ErrorType.InvalidCredential);


    }
}
