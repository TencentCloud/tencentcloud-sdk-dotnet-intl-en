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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class AddressTemplateGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP address template group name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateGroupName")]
        public string AddressTemplateGroupName{ get; set; }

        /// <summary>
        /// IP address template group instance ID, such as `ipmg-dih8xdbq`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateGroupId")]
        public string AddressTemplateGroupId{ get; set; }

        /// <summary>
        /// IP address template ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateIdSet")]
        public string[] AddressTemplateIdSet{ get; set; }

        /// <summary>
        /// Creation Time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// IP address template instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateSet")]
        public AddressTemplateItem[] AddressTemplateSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddressTemplateGroupName", this.AddressTemplateGroupName);
            this.SetParamSimple(map, prefix + "AddressTemplateGroupId", this.AddressTemplateGroupId);
            this.SetParamArraySimple(map, prefix + "AddressTemplateIdSet.", this.AddressTemplateIdSet);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "AddressTemplateSet.", this.AddressTemplateSet);
        }
    }
}

