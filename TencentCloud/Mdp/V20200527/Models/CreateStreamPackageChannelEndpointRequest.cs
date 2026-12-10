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

    public class CreateStreamPackageChannelEndpointRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Channel ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Endpoint name, which must contain 1 to 32 characters and supports digits, letters, and underscores
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Authentication information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthInfo")]
        public EndpointAuthInfo AuthInfo{ get; set; }

        /// <summary>
        /// Endpoint protocol type, supports HLS, DASH, CMAF (only HLS type input can create CMAF Endpoint).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Mainifest name, default is main.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Manifest")]
        public string Manifest{ get; set; }

        /// <summary>
        /// Whether to turn on the TimeShift function, true: on, false: off, the default is off.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeShiftEnable")]
        public bool? TimeShiftEnable{ get; set; }

        /// <summary>
        /// The number of days to look back in TimeShift, up to 30 days is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeShiftDuration")]
        public ulong? TimeShiftDuration{ get; set; }

        /// <summary>
        /// Enable DRM. This is only effective for CMAF protocol.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMEnabled")]
        public bool? DRMEnabled{ get; set; }

        /// <summary>
        /// DRM configuration information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMInfo")]
        public DRMInfo DRMInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "AuthInfo.", this.AuthInfo);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Manifest", this.Manifest);
            this.SetParamSimple(map, prefix + "TimeShiftEnable", this.TimeShiftEnable);
            this.SetParamSimple(map, prefix + "TimeShiftDuration", this.TimeShiftDuration);
            this.SetParamSimple(map, prefix + "DRMEnabled", this.DRMEnabled);
            this.SetParamObj(map, prefix + "DRMInfo.", this.DRMInfo);
        }
    }
}

