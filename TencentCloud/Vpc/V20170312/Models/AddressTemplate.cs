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

    public class AddressTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP address template name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateName")]
        public string AddressTemplateName{ get; set; }

        /// <summary>
        /// The unique ID of the IP address template instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressTemplateId")]
        public string AddressTemplateId{ get; set; }

        /// <summary>
        /// IP address information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressSet")]
        public string[] AddressSet{ get; set; }

        /// <summary>
        /// Creation Time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// IP address information with remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressExtraSet")]
        public AddressInfo[] AddressExtraSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddressTemplateName", this.AddressTemplateName);
            this.SetParamSimple(map, prefix + "AddressTemplateId", this.AddressTemplateId);
            this.SetParamArraySimple(map, prefix + "AddressSet.", this.AddressSet);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "AddressExtraSet.", this.AddressExtraSet);
        }
    }
}

