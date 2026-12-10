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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class ManageClsTopicDomainsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Logset ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogsetId")]
        public string LogsetId{ get; set; }

        /// <summary>
        /// Log topic ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Specifies whether to access CDN or ECDN. Valid values: `cdn` (default) and `ecdn`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Channel")]
        public string Channel{ get; set; }

        /// <summary>
        /// Domain name region configuration. Note: if this field is empty, it means to unbind all domain names from the corresponding topic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainAreaConfigs")]
        public DomainAreaConfig[] DomainAreaConfigs{ get; set; }

        /// <summary>
        /// Specifies whether to inherit the domain name tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InheritDomainTags")]
        public bool? InheritDomainTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LogsetId", this.LogsetId);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "Channel", this.Channel);
            this.SetParamArrayObj(map, prefix + "DomainAreaConfigs.", this.DomainAreaConfigs);
            this.SetParamSimple(map, prefix + "InheritDomainTags", this.InheritDomainTags);
        }
    }
}

