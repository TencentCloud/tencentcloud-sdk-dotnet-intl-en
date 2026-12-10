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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class CreateIVRSessionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application id (required) can be found at https://console.cloud.tencent.com/ccc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// Called.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callee")]
        public string Callee{ get; set; }

        /// <summary>
        /// Specified ivr id. currently, it supports inbound and automatic outbound types.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IVRId")]
        public long? IVRId{ get; set; }

        /// <summary>
        /// List of calling numbers.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callers")]
        public string[] Callers{ get; set; }

        /// <summary>
        /// Custom variable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Variables")]
        public Variable[] Variables{ get; set; }

        /// <summary>
        /// User data.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUI")]
        public string UUI{ get; set; }

        /// <summary>
        /// Maximum ringing duration. auto hang up when the duration threshold is reached. only own number supports this parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRingTimeoutSecond")]
        public long? MaxRingTimeoutSecond{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "Callee", this.Callee);
            this.SetParamSimple(map, prefix + "IVRId", this.IVRId);
            this.SetParamArraySimple(map, prefix + "Callers.", this.Callers);
            this.SetParamArrayObj(map, prefix + "Variables.", this.Variables);
            this.SetParamSimple(map, prefix + "UUI", this.UUI);
            this.SetParamSimple(map, prefix + "MaxRingTimeoutSecond", this.MaxRingTimeoutSecond);
        }
    }
}

