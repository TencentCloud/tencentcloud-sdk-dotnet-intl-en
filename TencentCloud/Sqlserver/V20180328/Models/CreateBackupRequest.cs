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

    public class CreateBackupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Backup policy (0: instance backup, 1: multi-database backup)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public long? Strategy{ get; set; }

        /// <summary>
        /// List of names of databases to be backed up (required only for multi-database backup)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBNames")]
        public string[] DBNames{ get; set; }

        /// <summary>
        /// (Required) Instance ID in the format of mssql-i1z41iwd
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Backup name. If this parameter is left empty, a backup name in the format of "[Instance ID]_[Backup start timestamp]" will be automatically generated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupName")]
        public string BackupName{ get; set; }

        /// <summary>
        /// Backup storage policy. 0: Follow the custom backup retention policy; 1: Follow the instance lifecycle until the instance is eliminated. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageStrategy")]
        public long? StorageStrategy{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamArraySimple(map, prefix + "DBNames.", this.DBNames);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "BackupName", this.BackupName);
            this.SetParamSimple(map, prefix + "StorageStrategy", this.StorageStrategy);
        }
    }
}

