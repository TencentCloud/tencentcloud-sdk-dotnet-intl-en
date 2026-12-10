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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class Ability : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether a secondary AZ is supported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportSlaveZone")]
        public string IsSupportSlaveZone{ get; set; }

        /// <summary>
        /// <p>The causes for no support from the availability zone</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonsupportSlaveZoneReason")]
        public string NonsupportSlaveZoneReason{ get; set; }

        /// <summary>
        /// <p>Whether RO instance is supported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportRo")]
        public string IsSupportRo{ get; set; }

        /// <summary>
        /// <p>Reasons for no support for RO instances</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NonsupportRoReason")]
        public string NonsupportRoReason{ get; set; }

        /// <summary>
        /// <p>Whether manual snapshot backup initiation is supported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportManualSnapshot")]
        public string IsSupportManualSnapshot{ get; set; }

        /// <summary>
        /// <p>Whether transparent data encryption is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportTransparentDataEncryption")]
        public string IsSupportTransparentDataEncryption{ get; set; }

        /// <summary>
        /// <p>Reasons for no support for transparent data encryption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportTransparentDataEncryptionReason")]
        public string NoSupportTransparentDataEncryptionReason{ get; set; }

        /// <summary>
        /// <p>Whether manual initiation of logical backup is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportManualLogic")]
        public string IsSupportManualLogic{ get; set; }

        /// <summary>
        /// <p>Whether global encryption can be enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportGlobalEncryption")]
        public string IsSupportGlobalEncryption{ get; set; }

        /// <summary>
        /// <p>The causes for no support for global encryption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportGlobalEncryptionReason")]
        public string NoSupportGlobalEncryptionReason{ get; set; }

        /// <summary>
        /// <p>Status code for reasons of no support for transparent encryption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportTransparentDataEncryptionReasonCode")]
        public string NoSupportTransparentDataEncryptionReasonCode{ get; set; }

        /// <summary>
        /// <p>Status code for the reason why global encryption is not supported</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoSupportGlobalEncryptionReasonCode")]
        public string NoSupportGlobalEncryptionReasonCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsSupportSlaveZone", this.IsSupportSlaveZone);
            this.SetParamSimple(map, prefix + "NonsupportSlaveZoneReason", this.NonsupportSlaveZoneReason);
            this.SetParamSimple(map, prefix + "IsSupportRo", this.IsSupportRo);
            this.SetParamSimple(map, prefix + "NonsupportRoReason", this.NonsupportRoReason);
            this.SetParamSimple(map, prefix + "IsSupportManualSnapshot", this.IsSupportManualSnapshot);
            this.SetParamSimple(map, prefix + "IsSupportTransparentDataEncryption", this.IsSupportTransparentDataEncryption);
            this.SetParamSimple(map, prefix + "NoSupportTransparentDataEncryptionReason", this.NoSupportTransparentDataEncryptionReason);
            this.SetParamSimple(map, prefix + "IsSupportManualLogic", this.IsSupportManualLogic);
            this.SetParamSimple(map, prefix + "IsSupportGlobalEncryption", this.IsSupportGlobalEncryption);
            this.SetParamSimple(map, prefix + "NoSupportGlobalEncryptionReason", this.NoSupportGlobalEncryptionReason);
            this.SetParamSimple(map, prefix + "NoSupportTransparentDataEncryptionReasonCode", this.NoSupportTransparentDataEncryptionReasonCode);
            this.SetParamSimple(map, prefix + "NoSupportGlobalEncryptionReasonCode", this.NoSupportGlobalEncryptionReasonCode);
        }
    }
}

