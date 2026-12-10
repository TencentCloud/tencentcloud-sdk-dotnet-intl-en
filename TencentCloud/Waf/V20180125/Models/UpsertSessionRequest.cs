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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class UpsertSessionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// Session source location
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Extraction category
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// Extract key or initial match mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyOrStartMat")]
        public string KeyOrStartMat{ get; set; }

        /// <summary>
        /// End match mode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndMat")]
        public string EndMat{ get; set; }

        /// <summary>
        /// Start offset position
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartOffset")]
        public string StartOffset{ get; set; }

        /// <summary>
        /// End offset position
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndOffset")]
        public string EndOffset{ get; set; }

        /// <summary>
        /// Version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Edition")]
        public string Edition{ get; set; }

        /// <summary>
        /// Session Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// ID corresponding to session
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionID")]
        public long? SessionID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "KeyOrStartMat", this.KeyOrStartMat);
            this.SetParamSimple(map, prefix + "EndMat", this.EndMat);
            this.SetParamSimple(map, prefix + "StartOffset", this.StartOffset);
            this.SetParamSimple(map, prefix + "EndOffset", this.EndOffset);
            this.SetParamSimple(map, prefix + "Edition", this.Edition);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamSimple(map, prefix + "SessionID", this.SessionID);
        }
    }
}

