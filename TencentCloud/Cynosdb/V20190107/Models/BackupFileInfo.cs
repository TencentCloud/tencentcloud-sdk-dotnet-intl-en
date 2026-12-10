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

    public class BackupFileInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Snapshot file ID. This field is abandoned. Please use BackupId.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public ulong? SnapshotId{ get; set; }

        /// <summary>
        /// <p>Backup file name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>Backup file size</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSize")]
        public ulong? FileSize{ get; set; }

        /// <summary>
        /// <p>Backup start time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>Backup completion time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FinishTime")]
        public string FinishTime{ get; set; }

        /// <summary>
        /// <p>Backup type: snapshot, snapshot backup; logic, logical backup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupType")]
        public string BackupType{ get; set; }

        /// <summary>
        /// <p>Backup method: auto, automatic backup; manual, manual backup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupMethod")]
        public string BackupMethod{ get; set; }

        /// <summary>
        /// <p>Backup file status: success: backup successful; fail: backup failed; creating: backup file being created; deleting: backup file being deleted</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupStatus")]
        public string BackupStatus{ get; set; }

        /// <summary>
        /// <p>Backup file time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotTime")]
        public string SnapshotTime{ get; set; }

        /// <summary>
        /// <p>Backup ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupId")]
        public long? BackupId{ get; set; }

        /// <summary>
        /// <p>Snapshot type. Available values: full (full); increment (incremental)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapShotType")]
        public string SnapShotType{ get; set; }

        /// <summary>
        /// <p>Backup file remarks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupName")]
        public string BackupName{ get; set; }

        /// <summary>
        /// <p>Region where backup files are located</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistRegions")]
        public BackupRegionAndIds[] ExistRegions{ get; set; }

        /// <summary>
        /// <p>Delivery status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyStatus")]
        public string CopyStatus{ get; set; }

        /// <summary>
        /// <p>Secret key id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptKeyId")]
        public string EncryptKeyId{ get; set; }

        /// <summary>
        /// <p>Key region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptRegion")]
        public string EncryptRegion{ get; set; }

        /// <summary>
        /// <p>Safe information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaultInfos")]
        public VaultInfo[] VaultInfos{ get; set; }

        /// <summary>
        /// <p>Backup periodic policy</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPeriodStrategy")]
        public string BackupPeriodStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "FileSize", this.FileSize);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "FinishTime", this.FinishTime);
            this.SetParamSimple(map, prefix + "BackupType", this.BackupType);
            this.SetParamSimple(map, prefix + "BackupMethod", this.BackupMethod);
            this.SetParamSimple(map, prefix + "BackupStatus", this.BackupStatus);
            this.SetParamSimple(map, prefix + "SnapshotTime", this.SnapshotTime);
            this.SetParamSimple(map, prefix + "BackupId", this.BackupId);
            this.SetParamSimple(map, prefix + "SnapShotType", this.SnapShotType);
            this.SetParamSimple(map, prefix + "BackupName", this.BackupName);
            this.SetParamArrayObj(map, prefix + "ExistRegions.", this.ExistRegions);
            this.SetParamSimple(map, prefix + "CopyStatus", this.CopyStatus);
            this.SetParamSimple(map, prefix + "EncryptKeyId", this.EncryptKeyId);
            this.SetParamSimple(map, prefix + "EncryptRegion", this.EncryptRegion);
            this.SetParamArrayObj(map, prefix + "VaultInfos.", this.VaultInfos);
            this.SetParamSimple(map, prefix + "BackupPeriodStrategy", this.BackupPeriodStrategy);
        }
    }
}

