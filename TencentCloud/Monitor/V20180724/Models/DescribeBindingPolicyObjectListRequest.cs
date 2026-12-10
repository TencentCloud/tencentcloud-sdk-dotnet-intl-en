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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribeBindingPolicyObjectListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The value is fixed to monitor.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// Policy group ID. If the ID is in the format of “policy-xxxx”, please enter it in the `PolicyId` field. Enter 0 in this field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// Alarm policy ID in the format of “policy-xxxx”. If a value has been entered in this field, you can enter 0 in the `GroupId` field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// The number of alarm objects returned each time. Value range: 1-100. Default value: 20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Offset, which starts from 0 and is set to 0 by default. For example, the parameter `Offset=0&Limit=20` returns the zeroth to 19th alarm objects, and `Offset=20&Limit=20` returns the 20th to 39th alarm objects, and so on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Dimensions of filtering objects.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dimensions")]
        public DescribeBindingPolicyObjectListDimension[] Dimensions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArrayObj(map, prefix + "Dimensions.", this.Dimensions);
        }
    }
}

