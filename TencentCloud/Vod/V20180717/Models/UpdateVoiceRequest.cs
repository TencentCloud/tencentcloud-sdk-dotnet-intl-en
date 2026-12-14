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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class UpdateVoiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Voice ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>Fields of the updated voice.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceFields")]
        public VoiceUpdateFields VoiceFields{ get; set; }

        /// <summary>
        /// <p>Model name. If not specified, the MiniMax model is used by default.</p> Valid values: <ul><li><p>MiniMax </p></li><li><p>ElevenLabs</p></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>VOD application ID. From December 25, 2023, customers who activate on-demand services must fill in this field with the app ID to access resources in on-demand applications, whether in the default application or a newly created application.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public string SubAppId{ get; set; }

        /// <summary>
        /// <p>Extended parameters in the format of a JSON string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParam")]
        public string ExtParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamObj(map, prefix + "VoiceFields.", this.VoiceFields);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "ExtParam", this.ExtParam);
        }
    }
}

