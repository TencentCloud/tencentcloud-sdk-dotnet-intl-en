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

namespace TencentCloud.Teo.V20220106.Models
{
    using System.Collections.Generic;

    public class CreatePrefetchTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the site
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// List of resources to be pre-warmed, for example:
        /// http://www.example.com/example.txt
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Targets")]
        public string[] Targets{ get; set; }

        /// <summary>
        /// Specifies whether to encode the URL
        /// Note that if it’s enabled, the purging is based on the converted URLs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeUrl")]
        public bool? EncodeUrl{ get; set; }

        /// <summary>
        /// HTTP header information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public Header[] Headers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArraySimple(map, prefix + "Targets.", this.Targets);
            this.SetParamSimple(map, prefix + "EncodeUrl", this.EncodeUrl);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
        }
    }
}

