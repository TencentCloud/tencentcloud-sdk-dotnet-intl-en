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

    public class CloudNativeAPIGatewayLLMModelServiceRouteModelNameStrategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ModelService ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>Matched ModelService.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchModelName")]
        public string MatchModelName{ get; set; }

        /// <summary>
        /// <p>Rewrite model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteModelName")]
        public string RewriteModelName{ get; set; }

        /// <summary>
        /// <p>Standard model name corresponding to ModelServiceId in the current model name matching routing entry. An empty value indicates that it is not configured. It can be configured only for TIONE model services. A non-empty value can contain up to 256 bytes and supports Chinese characters, English letters, digits, underscores, and hyphens. It must start with a Chinese character, English letter, or digit. Different model APIs within the same gateway cannot use the same standard model name. If the same model service is configured in multiple places within the same model API, the standard model name must be consistent.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "MatchModelName", this.MatchModelName);
            this.SetParamSimple(map, prefix + "RewriteModelName", this.RewriteModelName);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

