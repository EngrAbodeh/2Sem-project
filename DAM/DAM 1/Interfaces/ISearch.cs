using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAM_1
{
    public interface IDamPictureProvider
    {
        byte[] GetPicture(int productId);
    }
}
