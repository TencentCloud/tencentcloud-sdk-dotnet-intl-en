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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWConsumerGroupBrief : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Consumer group name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Consumer group Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupId")]
        public string ConsumerGroupId{ get; set; }

        /// <summary>
        /// <p>Current display path of the consumer group (organization node). Optional. When the gateway version is 3.9.8 or later, TokenUsageList is populated from the current directory of Kong CP to display the location of the group to which the consumer directly belongs. A deterministic path is used for multiple parent nodes. This parameter can be omitted for earlier versions, when no path is available, or for APIs that do not populate this metadata. The frontend falls back to Name when this parameter is absent.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupPath")]
        public string ConsumerGroupPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ConsumerGroupId", this.ConsumerGroupId);
            this.SetParamSimple(map, prefix + "ConsumerGroupPath", this.ConsumerGroupPath);
        }
    }
}

