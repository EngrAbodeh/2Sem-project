using System.Collections.Generic;
using Npgsql;

namespace PIM.Data.Queries;

public class DeleteSingleQuery : QueryBase
{
    public DeleteSingleQuery(Dictionary<string, object?> parameters) : base(parameters)
    {
        base.query = "DELETE FROM types WHERE product = (@id);\nDELETE FROM products WHERE sku = (@id);";
    }

    public override object MapFromReader(NpgsqlDataReader reader)
    {
        throw new System.NotImplementedException();
    }
}


/*
 * Step 1: Find product using product SKU
 * Step 2: Find all entries needed to be deleted
 * Step 3: Make sure the deletion is safe and done in the correct order
 * Step 4: DELETE the entry
 * Step 5: Test
 * Step 6: Push changes to Remove_From_Database branch
 * Step 7: Create button in GUI
 * Step 8: Create handler to enable textbox for product SKU input
 * Step 9: Create a submit button to call RemoveSingleQuery taking the SKU as parameter
 * Step 10: Inform user of success/fail and disable textbox
 * Step 11: Test
 * Step 12: Push and create merge request for review
 *
 * Maybe show the user the product chosen and an "Is this what you want to delete?" button to confirm deletion
 * 
 */