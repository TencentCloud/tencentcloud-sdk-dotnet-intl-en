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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeNodeSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Node type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// Node type name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// Types array.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public NodeSpecType[] Types{ get; set; }

        /// <summary>
        /// List of cloud-hosted node instance specifications.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmnTypes")]
        public NodeSpecType[] CmnTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamArrayObj(map, prefix + "Types.", this.Types);
            this.SetParamArrayObj(map, prefix + "CmnTypes.", this.CmnTypes);
        }
    }
}

