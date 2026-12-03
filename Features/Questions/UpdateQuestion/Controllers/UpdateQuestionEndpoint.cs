using exam_system.Features.Questions.UpdateQuestion.Commands;
using exam_system.Features.Questions.UpdateQuestion.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Questions.UpdateQuestion.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class UpdateQuestionEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public UpdateQuestionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("{id}")]
        public async Task<EndpointResponse> Update([FromRoute] Guid id,[FromBody] UpdateQuestionRequestViewModel request,CancellationToken cancellationToken)
        {
            var command = new UpdateQuestionCommand(id,request.QuestionText,request.Explanation);

            var result = await _mediator.Send(command,cancellationToken);

            var response = ResultMapper.Map(result,successMessage: "Question updated successfully.");
            Response.StatusCode = response.StatusCode;
            return response;
        }
    }
}