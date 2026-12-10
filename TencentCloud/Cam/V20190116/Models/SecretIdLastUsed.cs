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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class SecretIdLastUsed : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Key ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretId")]
        public string SecretId{ get; set; }

        /// <summary>
        /// The date when the key ID was last used (the value is obtained one day later).
        /// Note: this field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastUsedDate")]
        public string LastUsedDate{ get; set; }

        /// <summary>
        /// The most recent date the key was accessed
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastSecretUsedDate")]
        public ulong? LastSecretUsedDate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretId", this.SecretId);
            this.SetParamSimple(map, prefix + "LastUsedDate", this.LastUsedDate);
            this.SetParamSimple(map, prefix + "LastSecretUsedDate", this.LastSecretUsedDate);
        }
    }
}

