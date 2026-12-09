using exam_system.Features.Questions.CreateQuestion.Commands;
using exam_system.Features.Questions.CreateQuestion.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Questions.CreateQuestion.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class CreateQuestionEndpoint : ParentController
    {
        private readonly IMediator _mediator;
        public CreateQuestionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<EndpointResponse<Guid>> Create([FromBody] CreateQuestionRequestViewModel request,CancellationToken cancellationToken)
        {
            var command = new CreateQuestionCommand(request.QuestionText,request.Explanation);

            var result = await _mediator.Send(command,cancellationToken);

            var response = ResultMapper.Map(
                result,
                id => id,
                successMessage: "Question created successfully.",
                successStatusCode: StatusCodes.Status201Created);
            Response.StatusCode = response.StatusCode;
            return response;
        }
    }
}
