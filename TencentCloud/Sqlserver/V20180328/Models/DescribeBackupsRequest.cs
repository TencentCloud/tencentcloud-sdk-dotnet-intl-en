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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class DescribeBackupsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start name (yyyy-MM-dd HH:mm:ss)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time (yyyy-MM-dd HH:mm:ss)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Instance ID in the format of mssql-njj2mtpl
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Number of results per page. Value range: 1-100. Default value: 20
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Page number. Default value: 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Filter by backup name. If this parameter is left empty, backup name will not be used in filtering.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupName")]
        public string BackupName{ get; set; }

        /// <summary>
        /// Filter by backup policy. Valid values: 0 (instance backup), 1 (multi-database backup). If this parameter is left empty, backup policy will not be used in filtering.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public long? Strategy{ get; set; }

        /// <summary>
        /// Filter by backup mode. Valid values: `0` (scheduled backup); `1` (manual backup); `2` (archive backup). Default value: `2`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupWay")]
        public long? BackupWay{ get; set; }

        /// <summary>
        /// Filter by backup ID. If this parameter is left empty, backup ID will not be used in filtering.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupId")]
        public ulong? BackupId{ get; set; }

        /// <summary>
        /// Filter backups by the database name. If the parameter is left empty, this filter criteria will not take effect.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Whether to group backup files by backup task. Valid value: `0` (no), `1` (yes). Default value: `0`. This parameter is valid only for unarchived backup files.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Group")]
        public long? Group{ get; set; }

        /// <summary>
        /// Backup type. Valid values: `1` (data backup), `2` (log backup). Default value: `1`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Filter by backup file format. Valid values: `pkg` (archive file), `single` (Unarchived files).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupFormat")]
        public string BackupFormat{ get; set; }

        /// <summary>
        /// Backup storage policy. 0 - follow the custom backup retention policy; 1 - follow the instance lifecycle until the instance is eliminated. The default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageStrategy")]
        public long? StorageStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "BackupName", this.BackupName);
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamSimple(map, prefix + "BackupWay", this.BackupWay);
            this.SetParamSimple(map, prefix + "BackupId", this.BackupId);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "Group", this.Group);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "BackupFormat", this.BackupFormat);
            this.SetParamSimple(map, prefix + "StorageStrategy", this.StorageStrategy);
        }
    }
}

