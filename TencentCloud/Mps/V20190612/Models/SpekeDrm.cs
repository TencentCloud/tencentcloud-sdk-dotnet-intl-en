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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class SpekeDrm : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Resource tag. The field content is user-customized;
        /// Supports 1 to 128 characters consisting of digits, letters, underscores (_), and hyphens (-).
        /// This field corresponds to the cid field in the Speke request.
        /// Note: Different DRM vendors have different restrictions on this field (for example, SDMC Technology Co., Ltd. does not support this field containing underscores). For specific rules, check with the vendors.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// DRM manufacturer access address. This field content is obtained from the DRM manufacturer.
        /// 
        /// Note: Different DRM manufacturers have different limits on the number of substreams. For example, PallyCon cannot exceed 5 substreams, while DRMtoday supports stream encryption for a maximum of 9 substreams.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyServerUrl")]
        public string KeyServerUrl{ get; set; }

        /// <summary>
        /// Encryption initialization vector (32-byte hexadecimal string). This field content is user-customized.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vector")]
        public string Vector{ get; set; }

        /// <summary>
        /// Encryption method. Valid values:
        /// cbcs: PlayReady, Widevine, FairPlay, WideVine+FairPlay, Widevine+Playready, Playready+Fairplay, Widevine+Playready+Fairplay are supported.
        /// cenc: PlayReady, Widevine, and Widevine+Playready are supported.
        /// 
        /// If it is left unspecified:
        /// Use cbcs for FairPlay by default.
        /// Use cenc for PlayReady and Widevine by default.
        /// WideVine+FairPlay, Playready+Fairplay, Widevine+Playready+Fairplay default to cbcs.
        /// Use cenc for Widevine+PlayReady by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionMethod")]
        public string EncryptionMethod{ get; set; }

        /// <summary>
        /// Encryption rule for substreams. Default value: preset 0
        /// preset 0: use the same key to encrypt all substreams;
        /// preset1: use different keys for each substream;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionPreset")]
        public string EncryptionPreset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "KeyServerUrl", this.KeyServerUrl);
            this.SetParamSimple(map, prefix + "Vector", this.Vector);
            this.SetParamSimple(map, prefix + "EncryptionMethod", this.EncryptionMethod);
            this.SetParamSimple(map, prefix + "EncryptionPreset", this.EncryptionPreset);
        }
    }
}

