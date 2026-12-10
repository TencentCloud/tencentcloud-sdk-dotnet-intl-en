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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class DescribeCallInMetricsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application id (required) can be found at https://console.cloud.tencent.com/ccc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// Whether to return skill group dimension information or not (the default is "yes").
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnabledSkillGroup")]
        public bool? EnabledSkillGroup{ get; set; }

        /// <summary>
        /// Whether to return line dimension information or not (the default is "no").
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnabledNumber")]
        public bool? EnabledNumber{ get; set; }

        /// <summary>
        /// Filter skill group list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupIdList")]
        public long?[] GroupIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "EnabledSkillGroup", this.EnabledSkillGroup);
            this.SetParamSimple(map, prefix + "EnabledNumber", this.EnabledNumber);
            this.SetParamArraySimple(map, prefix + "GroupIdList.", this.GroupIdList);
        }
    }
}

