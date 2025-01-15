using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyyAssembly.JsonExt
{
    /// <summary>
    /// 键值模型
    /// </summary>
    public class KeyValue
    {
        public KeyValue(int key, string value)
        {
            Key = key; 
            Value = value;
        }

        /// <summary>
        /// 键
        /// </summary>
        public int Key { get; set; }
        
        /// <summary>
        /// 值
        /// </summary>
        public string Value { get; set; }
    }
}
