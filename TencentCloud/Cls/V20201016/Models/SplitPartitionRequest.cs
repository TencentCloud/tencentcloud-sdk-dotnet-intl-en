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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class SplitPartitionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Log topic ID
        /// -Obtain the log topic Id through [Get Log Topic List](https://www.tencentcloud.com/document/product/614/56454?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Partition Id to split
        /// -Get the Id of the partition to be split by [getting the partition list](https://www.tencentcloud.com/document/product/614/56470?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionId")]
        public long? PartitionId{ get; set; }

        /// <summary>
        /// Partition split hash key position, which is meaningful only if `Number=2` is set
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SplitKey")]
        public string SplitKey{ get; set; }

        /// <summary>
        /// Number of partitions to split into, which is optional. Default value: 2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Number")]
        public long? Number{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "PartitionId", this.PartitionId);
            this.SetParamSimple(map, prefix + "SplitKey", this.SplitKey);
            this.SetParamSimple(map, prefix + "Number", this.Number);
        }
    }
}

