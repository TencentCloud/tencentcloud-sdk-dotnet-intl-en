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

namespace TencentCloud.Cfg.V20210820.Models
{
    using System.Collections.Generic;

    public class DescribePolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Protection policy ID list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPolicyIdList")]
        public string[] TaskPolicyIdList{ get; set; }

        /// <summary>
        /// Protection policy status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPolicyStatus")]
        public string TaskPolicyStatus{ get; set; }

        /// <summary>
        /// Policy rule
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPolicyRule")]
        public string TaskPolicyRule{ get; set; }

        /// <summary>
        /// Process method when the guardrail policy takes effect. 1: sequential execution, 2: pausing.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskPolicyDealType")]
        public long? TaskPolicyDealType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TaskPolicyIdList.", this.TaskPolicyIdList);
            this.SetParamSimple(map, prefix + "TaskPolicyStatus", this.TaskPolicyStatus);
            this.SetParamSimple(map, prefix + "TaskPolicyRule", this.TaskPolicyRule);
            this.SetParamSimple(map, prefix + "TaskPolicyDealType", this.TaskPolicyDealType);
        }
    }
}

