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

    public class BinlogItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Binlog file name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>File size, unit: byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public long? FileSize{ get; set; }

        /// <summary>
        /// <p>Earliest transaction time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>Latest transaction time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>Binlog file ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogId")]
        public long? BinlogId{ get; set; }

        /// <summary>
        /// <p>Cross-region of binlog</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegions")]
        public string[] CrossRegions{ get; set; }

        /// <summary>
        /// <p>Backup delivery status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyStatus")]
        public string CopyStatus{ get; set; }

        /// <summary>
        /// <p>Safe information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaultInfos")]
        public VaultInfo[] VaultInfos{ get; set; }

        /// <summary>
        /// <p>Encryption key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptKeyId")]
        public string EncryptKeyId{ get; set; }

        /// <summary>
        /// <p>Key region for encryption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptRegion")]
        public string EncryptRegion{ get; set; }

        /// <summary>
        /// <p>Geographical distribution information of backups</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistRegions")]
        public BinlogRegionInfo[] ExistRegions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamSimple(map, prefix + "BinlogId", this.BinlogId);
            this.SetParamArraySimple(map, prefix + "CrossRegions.", this.CrossRegions);
            this.SetParamSimple(map, prefix + "CopyStatus", this.CopyStatus);
            this.SetParamArrayObj(map, prefix + "VaultInfos.", this.VaultInfos);
            this.SetParamSimple(map, prefix + "EncryptKeyId", this.EncryptKeyId);
            this.SetParamSimple(map, prefix + "EncryptRegion", this.EncryptRegion);
            this.SetParamArrayObj(map, prefix + "ExistRegions.", this.ExistRegions);
        }
    }
}

