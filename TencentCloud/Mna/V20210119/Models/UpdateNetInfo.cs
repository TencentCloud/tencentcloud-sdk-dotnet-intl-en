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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class UpdateNetInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Network type:
        /// Data
        /// 1:Wi-Fi
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Enable or disable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEnable")]
        public bool? DataEnable{ get; set; }

        /// <summary>
        /// Uplink speed limit: bit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UploadLimit")]
        public ulong? UploadLimit{ get; set; }

        /// <summary>
        /// Downstream speed limit: bit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DownloadLimit")]
        public ulong? DownloadLimit{ get; set; }

        /// <summary>
        /// NIC Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetInfoName")]
        public string NetInfoName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "DataEnable", this.DataEnable);
            this.SetParamSimple(map, prefix + "UploadLimit", this.UploadLimit);
            this.SetParamSimple(map, prefix + "DownloadLimit", this.DownloadLimit);
            this.SetParamSimple(map, prefix + "NetInfoName", this.NetInfoName);
        }
    }
}

