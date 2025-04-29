using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM.Data {
    class FindPath {
        //Put you files in the Files directory
        //Used like this:
        //string filePath = new FindPath("filename").GetPath();

        string filename;
        public FindPath(string filename) {
            this.filename = "\\" + filename;
        }
        public string GetPath() => FindLocalPath() + filename;
        public string FindLocalPath() {
            string localDir = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            localDir = localDir + "\\Files";
            return localDir;
        }
    }
}
