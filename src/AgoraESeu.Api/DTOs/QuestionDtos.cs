namespace AgoraESeu.Api.DTOs;

public record CreateQuestionRequest(string Content);
public record CreateAnswerRequest(string Content);

public record QuestionResponse(
    string Id,
    string Content,
    DateTime CreatedAt,
    UserBriefDto User,
    List<AnswerResponse> Answers
);

public record AnswerResponse(string Id, string Content, DateTime CreatedAt, UserBriefDto User);

