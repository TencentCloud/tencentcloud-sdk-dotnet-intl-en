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

namespace TencentCloud.Mdp.V20200527.Models
{
    using System.Collections.Generic;

    public class EndpointInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Endpoint name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Endpoint URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Endpoint authentication information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthInfo")]
        public EndpointAuthInfo AuthInfo{ get; set; }

        /// <summary>
        /// Endpoint protocol, supports `HLS`, `CMAF`, `CMAF-HLS`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Manifest name, default is main.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manifest")]
        public string Manifest{ get; set; }

        /// <summary>
        /// Whether to turn on the time shift function, true: on, false: off, the default is off.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeShiftEnable")]
        public bool? TimeShiftEnable{ get; set; }

        /// <summary>
        /// The number of days in the time shift window, up to 30 days. Valid when TimeShiftEnable is turned on.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeShiftDuration")]
        public ulong? TimeShiftDuration{ get; set; }

        /// <summary>
        /// Advertising insertion function switch.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSAIEnable")]
        public bool? SSAIEnable{ get; set; }

        /// <summary>
        /// Ad insertion function configuration information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSAIInfo")]
        public SSAIConf SSAIInfo{ get; set; }

        /// <summary>
        /// The customer-defined url parameter is inserted into the subscript at the specified position of the Endpoint url. The optional range of the subscript is: [0,3].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomUrlParamIndex")]
        public ulong? CustomUrlParamIndex{ get; set; }

        /// <summary>
        /// Customer-defined url parameters are inserted into the specified position of the Endpoint url based on the CustomUrlParamIndex.
        /// The parameters can only contain digits, letters, underscores (_), and hyphens (-), with a length of 1 to 64 chars.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomUrlParam")]
        public string CustomUrlParam{ get; set; }

        /// <summary>
        /// DRM switch. If it is turned on, only CMAF will take effect.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMEnabled")]
        public bool? DRMEnabled{ get; set; }

        /// <summary>
        /// DRM configuration information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMInfo")]
        public DRMInfo DRMInfo{ get; set; }

        /// <summary>
        /// The switch of absolute path.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AbsolutePathEnable")]
        public bool? AbsolutePathEnable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamObj(map, prefix + "AuthInfo.", this.AuthInfo);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Manifest", this.Manifest);
            this.SetParamSimple(map, prefix + "TimeShiftEnable", this.TimeShiftEnable);
            this.SetParamSimple(map, prefix + "TimeShiftDuration", this.TimeShiftDuration);
            this.SetParamSimple(map, prefix + "SSAIEnable", this.SSAIEnable);
            this.SetParamObj(map, prefix + "SSAIInfo.", this.SSAIInfo);
            this.SetParamSimple(map, prefix + "CustomUrlParamIndex", this.CustomUrlParamIndex);
            this.SetParamSimple(map, prefix + "CustomUrlParam", this.CustomUrlParam);
            this.SetParamSimple(map, prefix + "DRMEnabled", this.DRMEnabled);
            this.SetParamObj(map, prefix + "DRMInfo.", this.DRMInfo);
            this.SetParamSimple(map, prefix + "AbsolutePathEnable", this.AbsolutePathEnable);
        }
    }
}

