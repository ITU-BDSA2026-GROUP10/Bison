using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Bison.Tests.MocksAndStubs;

public class FakeCommentRepository : ICommentRepository
{
    List <CommentDTO> commentDTO = new List<CommentDTO>();
    public async Task<int> AddComments(Comment comment)
    {
        CommentDTO dto = new CommentDTO{PostId = comment.PostId, AuthorName = comment.Author.Name, Text = "", TimeStamp = comment.TimeStamp.ToString()};
        commentDTO.Add(dto);
        return comment.PostId;
    }
    public async Task<List<CommentDTO>> ReadCommentsWithID(int ID)
    {
        List <CommentDTO> result = new List<CommentDTO>();
        foreach (CommentDTO comment in commentDTO)
        {
            if (comment.PostId == ID) 
            {
                result.Add(comment);
            }
        }
        return result;
    }
    public async Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int page)
    {
        List <CommentDTO> result = new List<CommentDTO>();
        foreach (CommentDTO comment in commentDTO)
        {
            if (comment.AuthorName == author) 
            {
                result.Add(comment);
            }
        }
        return result;
    }
    
    public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteCommentsByAuthor(string author, int page)
    {
        throw new NotImplementedException();
    }
}
