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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class CreateMNPSubscribeMessageTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// <p>Mini program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Subscription message template library ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateLibraryId")]
        public string TemplateLibraryId{ get; set; }

        /// <summary>
        /// <p>Subscription message template keyword.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keywords")]
        public string[] Keywords{ get; set; }

        /// <summary>
        /// <p>Subscription message template scenario description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScenarioDescription")]
        public string ScenarioDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "TemplateLibraryId", this.TemplateLibraryId);
            this.SetParamArraySimple(map, prefix + "Keywords.", this.Keywords);
            this.SetParamSimple(map, prefix + "ScenarioDescription", this.ScenarioDescription);
        }
    }
}

