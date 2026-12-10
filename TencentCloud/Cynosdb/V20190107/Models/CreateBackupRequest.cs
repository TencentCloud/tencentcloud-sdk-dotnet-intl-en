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

    public class CreateBackupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Backup type. Available values: logic (logical backup); snapshot (physical backup).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupType")]
        public string BackupType{ get; set; }

        /// <summary>
        /// Database to be backed up. This parameter is valid only when BackupType is logic.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupDatabases")]
        public string[] BackupDatabases{ get; set; }

        /// <summary>
        /// Tables to be backed up. This parameter is valid only when BackupType is logic.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTables")]
        public DatabaseTables[] BackupTables{ get; set; }

        /// <summary>
        /// Alias name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupName")]
        public string BackupName{ get; set; }

        /// <summary>
        /// 	Information sent to the safe
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vaults")]
        public CreateBackupVaultItem[] Vaults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "BackupType", this.BackupType);
            this.SetParamArraySimple(map, prefix + "BackupDatabases.", this.BackupDatabases);
            this.SetParamArrayObj(map, prefix + "BackupTables.", this.BackupTables);
            this.SetParamSimple(map, prefix + "BackupName", this.BackupName);
            this.SetParamArrayObj(map, prefix + "Vaults.", this.Vaults);
        }
    }
}

