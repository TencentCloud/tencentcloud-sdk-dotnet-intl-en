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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribeTableLineageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Enumeration value of query direction.
        /// 
        /// - INPUT
        /// - OUTPUT
        /// - BOTH
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// Table information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public TableLineageInfo Data{ get; set; }

        /// <summary>
        /// Single Query Indegree, default 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputDepth")]
        public long? InputDepth{ get; set; }

        /// <summary>
        /// Single Query Outdegree, default 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputDepth")]
        public long? OutputDepth{ get; set; }

        /// <summary>
        /// Additional Parameters (Pass Caller Information)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public LineageParamRecord[] ExtParams{ get; set; }

        /// <summary>
        /// Filter Temporary Tables, default true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoreTemp")]
        public bool? IgnoreTemp{ get; set; }

        /// <summary>
        /// Recursively Query Number of Secondary Nodes, default is true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecursiveSecond")]
        public bool? RecursiveSecond{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "InputDepth", this.InputDepth);
            this.SetParamSimple(map, prefix + "OutputDepth", this.OutputDepth);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "IgnoreTemp", this.IgnoreTemp);
            this.SetParamSimple(map, prefix + "RecursiveSecond", this.RecursiveSecond);
        }
    }
}

