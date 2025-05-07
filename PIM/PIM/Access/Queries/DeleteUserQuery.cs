using System.Collections.Generic;
using Npgsql;
using PIM.Data.Queries;
using PIM.Models;

namespace PIM.Access.Queries;

public class DeleteUserQuery : QueryBase
{
    public DeleteUserQuery(Dictionary<string, object?> parameters) : base(parameters)
    {
        base.query = "DELETE FROM users WHERE username = @user";
    }
}