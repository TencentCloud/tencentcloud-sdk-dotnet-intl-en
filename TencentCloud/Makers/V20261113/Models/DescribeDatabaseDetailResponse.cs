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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class DescribeDatabaseDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the platform-hosted PostgreSQL database.</p><p>ID of the platform-hosted PostgreSQL database, in the format of "makers-" plus 8 lowercase letters or digits</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>Database name.</p><p>Database name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Display name of the database.</p><p>Display name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Active plan. Quotas are calculated based on this plan.</p><p>Plan derived from the site. Valid values: plan-free, plan-makers-pro, and plan-makers-business. The maximum number of databases is calculated based on this plan.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Plan")]
        public string Plan{ get; set; }

        /// <summary>
        /// <p>Region where the database resides, not the region for public request access.</p><p>Region where the database resides. Valid values: ap-guangzhou and ap-singapore. This is the database region, not the public parameter Region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Workspace to which the database belongs.</p><p>Site to which the database belongs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Database status. Valid values: CREATING, READY, MIGRATING, DELETING, DELETED, and FAILED.</p><p>Database status. Valid values: CREATING, READY, MIGRATING, DELETING, DELETED, and FAILED</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Error code for database creation failure, for example, ProvisionFailed. It is null when the creation succeeds.</p><p>Error code. It is empty when the creation succeeds</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureCode")]
        public string FailureCode{ get; set; }

        /// <summary>
        /// <p>Indicates whether the database is set to read-only due to storage exceeding the limit. It is false when the query fails.</p><p>It is true when the storage reaches the quota and the database has been set to read-only. It is false when the query fails.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageOverLimit")]
        public bool? StorageOverLimit{ get; set; }

        /// <summary>
        /// <p>Data API hostname. It is not returned when unavailable.</p><p>Data API hostname. It is not returned when the region is unknown.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataApiHost")]
        public string DataApiHost{ get; set; }

        /// <summary>
        /// <p>Data API URL. It is not returned when unavailable.</p><p>Data API URL, in the format of https://{DataApiHost}/rest/v1. It is not returned when the region is unknown.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataApiUrl")]
        public string DataApiUrl{ get; set; }

        /// <summary>
        /// <p>Public Data API key, starting with pk_. It is not returned when unavailable.</p><p>Public Data API key, starting with pk_. It is not returned when it is not in the ledger. The sk_ key is only issued in RevealDatabaseCredential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishableKey")]
        public string PublishableKey{ get; set; }

        /// <summary>
        /// <p>Creation time.</p><p>Creation time, in ISO 8601 format</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// <p>Last modification time.</p><p>Last modification time, in ISO 8601 format</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedOn")]
        public string ModifiedOn{ get; set; }

        /// <summary>
        /// <p>Actual disk usage of the database, in bytes. It is returned only when the database is READY and the usage is read. The default value is not 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageUsedBytes")]
        public long? StorageUsedBytes{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Plan", this.Plan);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "FailureCode", this.FailureCode);
            this.SetParamSimple(map, prefix + "StorageOverLimit", this.StorageOverLimit);
            this.SetParamSimple(map, prefix + "DataApiHost", this.DataApiHost);
            this.SetParamSimple(map, prefix + "DataApiUrl", this.DataApiUrl);
            this.SetParamSimple(map, prefix + "PublishableKey", this.PublishableKey);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "ModifiedOn", this.ModifiedOn);
            this.SetParamSimple(map, prefix + "StorageUsedBytes", this.StorageUsedBytes);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

