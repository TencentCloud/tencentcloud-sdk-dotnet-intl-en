/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Dbbrain.V20210527.Models
{
    using System.Collections.Generic;

    public class RedisPreKeySpaceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Average element length
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AveElementSize")]
        public long? AveElementSize{ get; set; }

        /// <summary>
        /// Total memory usage in bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Length")]
        public long? Length{ get; set; }

        /// <summary>
        /// Key prefix
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyPreIndex")]
        public string KeyPreIndex{ get; set; }

        /// <summary>
        /// The number of elements
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCount")]
        public long? ItemCount{ get; set; }

        /// <summary>
        /// The number of keys
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// The max element length
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxElementSize")]
        public long? MaxElementSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AveElementSize", this.AveElementSize);
            this.SetParamSimple(map, prefix + "Length", this.Length);
            this.SetParamSimple(map, prefix + "KeyPreIndex", this.KeyPreIndex);
            this.SetParamSimple(map, prefix + "ItemCount", this.ItemCount);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "MaxElementSize", this.MaxElementSize);
        }
    }
}

