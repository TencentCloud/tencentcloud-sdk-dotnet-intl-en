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

namespace TencentCloud.Tcmpp.V20240801.Models
{
    using System.Collections.Generic;

    public class DescribeSimpleApplicationInfoListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Pagination offset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of results per page
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Platform ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// Query keywords (application name)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// Whether TCMPP Assistant is loaded
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadAssistantApp")]
        public bool? LoadAssistantApp{ get; set; }

        /// <summary>
        /// Mini program ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "LoadAssistantApp", this.LoadAssistantApp);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
        }
    }
}

