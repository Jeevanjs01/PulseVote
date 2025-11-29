using Microsoft.EntityFrameworkCore;
using PulseVote.Commands;
using PulseVote.Data;
using PulseVote.Handlers;
using PulseVote.Hubs;
using PulseVote.Queries;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<PulseVoteDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Command Handlers
builder.Services.AddScoped<ICommandHandler<CreatePollCommand>, CreatePollCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdatePollCommand>, UpdatePollCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeletePollCommand>, DeletePollCommandHandler>();
builder.Services.AddScoped<ICommandHandler<VoteCommand>, VoteCommandHandler>();

// Register Query Handlers
builder.Services.AddScoped<IQueryHandler<GetAllPollsQuery, List<PulseVote.DTOs.PollResponseDto>>, GetAllPollsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPollByIdQuery, PulseVote.DTOs.PollResponseDto>, GetPollByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetPollResultsQuery, PulseVote.DTOs.PollResultDto>, GetPollResultsQueryHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<VoteHub>("/voteHub");

app.Run();
